class Solution {
    public boolean canVisitAllRooms(List<List<Integer>> rooms) {
        boolean[] entered = new boolean[rooms.size()];
        Deque<Integer> stack = new ArrayDeque<>();
        entered[0] = true;
        stack.push(0);
        int count = 1;
        while (!stack.isEmpty()) {
            int room = stack.pop();
            for (int key : rooms.get(room)) {
                if (!entered[key]) {
                    entered[key] = true;
                    count++;
                    stack.push(key);
                }
            }
        }
        return count == rooms.size();
    }
}
