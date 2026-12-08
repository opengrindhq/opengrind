CREATE TABLE call_log (
  call_id    INTEGER PRIMARY KEY,
  caller_id  INTEGER NOT NULL,  -- user who dialled; never equal to callee_id
  callee_id  INTEGER NOT NULL,  -- user who was rung
  placed_at  TEXT NOT NULL      -- start of the call, 'YYYY-MM-DD HH:MM:SS' (local time)
);
