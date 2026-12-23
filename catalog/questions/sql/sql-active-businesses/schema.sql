CREATE TABLE venue_tallies (
  venue_id    INTEGER NOT NULL,   -- the venue (a business)
  tally_kind  TEXT NOT NULL,      -- what was counted, such as 'bookings', 'complaints', 'events'
  tally_count INTEGER NOT NULL,   -- how many of this kind the venue had, 0 or more
  PRIMARY KEY (venue_id, tally_kind)
);
