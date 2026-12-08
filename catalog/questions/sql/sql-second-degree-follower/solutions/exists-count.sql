SELECT g.handle, COUNT(DISTINCT f.watcher_id) AS watcher_count
FROM gardeners g
JOIN watches f ON f.watched_id = g.gardener_id AND f.watcher_id <> g.gardener_id
WHERE EXISTS (
  SELECT 1 FROM watches o
  WHERE o.watcher_id = g.gardener_id AND o.watched_id <> g.gardener_id
)
GROUP BY g.gardener_id, g.handle
ORDER BY g.handle;
