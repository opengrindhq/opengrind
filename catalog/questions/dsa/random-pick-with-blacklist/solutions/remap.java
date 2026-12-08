class Solution {
    private final int size;
    private final HashMap<Integer, Integer> remap = new HashMap<>();
    private final Random random = new Random();

    public Solution(int n, int[] blacklist, int blacklistSize) {
        this.size = n - blacklistSize;
        HashSet<Integer> blocked = new HashSet<>();
        for (int b : blacklist) blocked.add(b);
        // The next free value at or above the new range.
        int candidate = size;
        for (int b : blacklist) {
            if (b < size) {
                while (blocked.contains(candidate)) candidate++;
                remap.put(b, candidate++);
            }
        }
    }

    public int pick() {
        int r = random.nextInt(size);
        return remap.getOrDefault(r, r);
    }
}
