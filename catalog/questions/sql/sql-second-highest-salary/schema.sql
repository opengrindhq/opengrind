CREATE TABLE deckhands (
  deckhand_id INTEGER PRIMARY KEY,
  name        TEXT NOT NULL,
  hourly_rate INTEGER NOT NULL  -- pounds per hour; never NULL
);
