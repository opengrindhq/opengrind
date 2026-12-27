class FileSharing {
    // User ID -> the chunks that user owns. A TreeMap walks the users in ID order.
    private final Map<Integer, Set<Integer>> owned = new TreeMap<>();

    public FileSharing(int m) {}

    public int join(int[] ownedChunks) {
        int userId = 1;
        while (owned.containsKey(userId)) {
            userId++;
        }
        Set<Integer> chunks = new HashSet<>();
        for (int chunk : ownedChunks) {
            chunks.add(chunk);
        }
        owned.put(userId, chunks);
        return userId;
    }

    public void leave(int userId) {
        owned.remove(userId);
    }

    public int[] request(int userId, int chunkId) {
        // Read the owners before adding the user who asks.
        List<Integer> holders = new ArrayList<>();
        for (int user : owned.keySet()) {
            if (owned.get(user).contains(chunkId)) {
                holders.add(user);
            }
        }
        if (!holders.isEmpty()) {
            owned.get(userId).add(chunkId);
        }
        int[] result = new int[holders.size()];
        for (int i = 0; i < result.length; i++) {
            result[i] = holders.get(i);
        }
        return result;
    }
}
