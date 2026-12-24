class Solution {
    private final int size;
    private final HashMap<Integer, Integer> standins = new HashMap<>();
    private final Random random = new Random();

    public Solution(int n, int[] blacklist, int blacklistSize) {
        this.size = n - blacklistSize;
        HashSet<Integer> blocked = new HashSet<>();
        for (int b : blacklist) blocked.add(b);
        // The next value past the draws that may be free.
        int candidate = size;
        for (int b : blacklist) {
            if (b < size) {
                while (blocked.contains(candidate)) candidate++;
                int free = candidate;
                standins.put(b, free);
                candidate = free + 1;
            }
        }
    }

    public int pick() {
        int r = random.nextInt(size);
        return standins.getOrDefault(r, r);
    }
}
