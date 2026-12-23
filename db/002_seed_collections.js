const fs = require('fs');
const path = '/docker-entrypoint-initdb.d/';

const db = db.getSiblingDB('jojo_game');

const collections = [
    'stands',
    'first_names',
    'last_names',
    'motivations',
    'wish',
    'events_childhood',
    'events_teenager',
    'events_main',
    'events_racer',
    'events_finale'
];

collections.forEach(function (name) {
    const file = path + name + '.json';
    if (!fs.existsSync(file)) {
        print('[002] Skip (no file): ' + name);
        return;
    }

    const lines = fs.readFileSync(file, 'utf8')
        .split('\n')
        .filter(function (l) { return l.trim().length > 0; });

    if (lines.length === 0) {
        print('[002] Skip (empty file): ' + name);
        return;
    }

    const docs = lines.map(function (l) { return EJSON.parse(l); });
    db.getCollection(name).insertMany(docs);
    print('[002] Inserted ' + docs.length + ' docs into ' + name);
});