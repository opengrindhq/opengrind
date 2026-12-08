-- The ban trigger fires only when `banned` really changes, and finding the posts a person voted on uses an index.
DROP TRIGGER users_ban_touches;
CREATE TRIGGER users_ban_touches AFTER UPDATE OF banned ON users WHEN OLD.banned IS NOT NEW.banned
BEGIN
  UPDATE users SET updated_at = datetime('now') WHERE id = NEW.id;
  UPDATE posts SET
    helpful = (SELECT COUNT(*) FROM votes v JOIN users u ON u.id = v.user_id WHERE v.post_id = posts.id AND v.status = 'live' AND u.banned = 0),
    flags = (SELECT COUNT(*) FROM post_flags f JOIN users u ON u.id = f.user_id WHERE f.post_id = posts.id AND u.banned = 0 AND f.created_at > COALESCE(posts.reviewed_at, '')),
    updated_at = datetime('now')
  WHERE id IN (SELECT post_id FROM votes WHERE user_id = NEW.id UNION SELECT post_id FROM post_flags WHERE user_id = NEW.id);
END;
CREATE INDEX votes_by_person ON votes(user_id);   -- one more row written per vote; post_flags already has an index that starts with the person
