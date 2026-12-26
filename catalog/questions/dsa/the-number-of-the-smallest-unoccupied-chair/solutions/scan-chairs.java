class Solution {
    public int smallestChair(int[][] times, int targetFriend) {
        Integer[] order = new Integer[times.length];
        for (int i = 0; i < order.length; i++) order[i] = i;
        Arrays.sort(order, (a, b) -> times[a][0] - times[b][0]);

        List<Integer> leavesAt = new ArrayList<>();  // leavesAt.get(c) is when the friend now on chair c leaves
        for (int i : order) {
            int arrive = times[i][0];
            int leave = times[i][1];
            int chair = 0;
            while (chair < leavesAt.size() && leavesAt.get(chair) > arrive) chair++;
            if (chair == leavesAt.size()) {
                leavesAt.add(leave);
            } else {
                leavesAt.set(chair, leave);
            }
            if (i == targetFriend) return chair;
        }
        return -1;
    }
}
