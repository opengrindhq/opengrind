class FileSharing {
    private int nextId = 1;
    private final PriorityQueue<Integer> freeIds = new PriorityQueue<>();
    private final Map<Integer, Set<Integer>> owned = new HashMap<>();
    private final Map<Integer, Set<Integer>> owners = new HashMap<>();

    public FileSharing(int m) {}

    public int join(int[] ownedChunks) {
        int userId = freeIds.isEmpty() ? nextId++ : freeIds.poll();
        Set<Integer> mine = owned.computeIfAbsent(userId, k -> new HashSet<>());
        for (int chunk : ownedChunks) {
            mine.add(chunk);
            owners.computeIfAbsent(chunk, k -> new TreeSet<>()).add(userId);
        }
        return userId;
    }

    public void leave(int userId) {
        Set<Integer> mine = owned.remove(userId);
        if (mine != null) {
            for (int chunk : mine) {
                owners.get(chunk).remove(userId);
            }
        }
        freeIds.add(userId);
    }

    public int[] request(int userId, int chunkId) {
        Set<Integer> holders = owners.getOrDefault(chunkId, new TreeSet<>());
        int[] result = new int[holders.size()];
        int i = 0;
        for (int u : holders) {
            result[i++] = u;
        }
        if (result.length > 0) {
            owned.computeIfAbsent(userId, k -> new HashSet<>()).add(chunkId);
            owners.computeIfAbsent(chunkId, k -> new TreeSet<>()).add(userId);
        }
        return result;
    }
}
