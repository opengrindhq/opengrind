CREATE TABLE venue_tallies (
  venue_id    INTEGER NOT NULL,   -- the venue (a business)
  tally_kind  TEXT NOT NULL,      -- kind of event, such as 'bookings', 'complaints', 'events'
  tally_count INTEGER NOT NULL,   -- times this kind was recorded for this venue, 0 or more
  PRIMARY KEY (venue_id, tally_kind)
);
