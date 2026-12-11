CREATE TABLE club_lifts (
  lift_id          INTEGER PRIMARY KEY,  -- one shared car trip to a trailhead
  driver_member    INTEGER NOT NULL,     -- member id of the person at the wheel
  passenger_member INTEGER NOT NULL      -- member id of the person given the lift; may equal driver_member
);
