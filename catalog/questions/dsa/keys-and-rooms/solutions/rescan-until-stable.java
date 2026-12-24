class Solution {
    public boolean canVisitAllRooms(List<List<Integer>> rooms) {
        boolean[] entered = new boolean[rooms.size()];
        entered[0] = true;
        int count = 1;
        boolean changed = true;
        while (changed) {
            changed = false;
            for (int room = 0; room < rooms.size(); room++) {
                if (entered[room]) {
                    for (int key : rooms.get(room)) {
                        if (!entered[key]) {
                            entered[key] = true;
                            count++;
                            changed = true;
                        }
                    }
                }
            }
        }
        return count == rooms.size();
    }
}
