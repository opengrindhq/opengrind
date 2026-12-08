class Solution {
    private Map<Integer, Integer> nextFree = new HashMap<>();  // a taken day points to the day to try next

    public int maxEvents(int[][] events) {
        int[][] sorted = events.clone();
        Arrays.sort(sorted, (a, b) -> Integer.compare(a[1], b[1]));
        nextFree = new HashMap<>();
        int attended = 0;
        for (int[] event : sorted) {
            int day = firstFree(event[0]);
            if (day <= event[1]) {
                nextFree.put(day, day + 1);
                attended++;
            }
        }
        return attended;
    }

    private int firstFree(int day) {
        int root = day;
        while (nextFree.containsKey(root)) root = nextFree.get(root);
        while (day != root) {
            int up = nextFree.get(day);
            nextFree.put(day, root);
            day = up;
        }
        return root;
    }
}
