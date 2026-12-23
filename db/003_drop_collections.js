const db = db.getSiblingDB('jojo_game');

const shouldDrop = process.env.DROP_DB === 'true';

if (!shouldDrop) {
    print('[003] DROP_DB=false - skip drop');
} else {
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
        if (db.getCollectionNames().includes(name)) {
            db.getCollection(name).drop();
            print('[003] Dropped collection: ' + name);
        }
    });
}