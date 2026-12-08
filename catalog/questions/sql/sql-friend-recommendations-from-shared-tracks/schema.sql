CREATE TABLE track_plays (
  play_id    INTEGER PRIMARY KEY,
  member_id  INTEGER NOT NULL,  -- the member who played the track
  track_id   INTEGER NOT NULL,  -- the track that was played
  played_on  TEXT NOT NULL     -- calendar day, 'YYYY-MM-DD'; a member can play a track many times
);

CREATE TABLE buddy_links (
  member_a  INTEGER NOT NULL,   -- one member of the friendship
  member_b  INTEGER NOT NULL,   -- the other member; the row may list them in either order
  PRIMARY KEY (member_a, member_b)
);
