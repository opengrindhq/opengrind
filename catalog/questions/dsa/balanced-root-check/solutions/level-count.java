class Solution {
    public boolean equalSideHeights(int[] values) {
        if (values[0] == -1) return true;
        int n = values.length;
        int[] left = new int[n];
        int[] right = new int[n];
        Arrays.fill(left, -1);
        Arrays.fill(right, -1);
        int[] order = new int[n];
        int head = 0, tail = 0;
        order[tail++] = 0;
        int nxt = 1;
        while (head < tail) {
            int node = order[head++];
            int leftEntry = nxt;
            int rightEntry = nxt + 1;
            nxt += 2;
            if (values[leftEntry] != -1) { left[node] = leftEntry; order[tail++] = leftEntry; }
            if (values[rightEntry] != -1) { right[node] = rightEntry; order[tail++] = rightEntry; }
        }

        List<Integer> heights = new ArrayList<>();
        for (int start : new int[] {left[0], right[0]}) {
            int count = 0;
            List<Integer> below = new ArrayList<>();
            if (start != -1) below.add(start);
            while (!below.isEmpty()) {
                List<Integer> layer = below;
                count++;
                below = new ArrayList<>();
                for (int x : layer) {
                    if (left[x] != -1) below.add(left[x]);
                    if (right[x] != -1) below.add(right[x]);
                }
            }
            heights.add(count);
        }
        return heights.get(0).equals(heights.get(1));
    }
}
