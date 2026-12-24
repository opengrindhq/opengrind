class Solution {
    private final int n;
    private final HashSet<Integer> blocked = new HashSet<>();
    private final Random random = new Random();

    public Solution(int n, int[] blacklist, int blacklistSize) {
        this.n = n;
        for (int b : blacklist) blocked.add(b);
    }

    public int pick() {
        // Draw until the value is not blacklisted.
        while (true) {
            int value = random.nextInt(n);
            if (!blocked.contains(value)) return value;
        }
    }
}
