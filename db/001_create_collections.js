const db = db.getSiblingDB('jojo_game');

const collections = [
    'events_childhood',
    'events_teenager',
    'events_main',
    'events_racer',
    'events_finale',
    'stands',
    'first_names',
    'last_names',
    'motivations',
    'wish'
];

collections.forEach(function (name) {
    if (!db.getCollectionNames().includes(name)) {
        db.createCollection(name);
        print('[001] Created collection: ' + name);
    } else {
        print('[001] Collection already exists: ' + name);
    }
});