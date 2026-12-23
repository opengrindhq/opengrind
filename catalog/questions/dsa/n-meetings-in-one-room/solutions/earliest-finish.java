class Solution {
    public int maxMeetings(int[] starts, int[] ends) {
        Integer[] order = new Integer[starts.length];
        for (int i = 0; i < order.length; i++) order[i] = i;
        Arrays.sort(order, (a, b) -> Integer.compare(ends[a], ends[b]));
        int count = 0, lastEnd = -1;
        for (int i : order) {
            // Every meeting taken so far ends by lastEnd, so one comparison is enough.
            if (starts[i] > lastEnd) {
                count++;
                lastEnd = ends[i];
            }
        }
        return count;
    }
}
