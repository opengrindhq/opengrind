class Solution {
    public boolean isPossible(int[] nums) {
        List<int[]> runs = new ArrayList<>();  // each open run as {last value, length}
        for (int x : nums) {
            int need = x - 1;
            List<Integer> takers = new ArrayList<>();
            for (int i = 0; i < runs.size(); i++) {
                if (runs.get(i)[0] == need) takers.add(i);
            }
            if (!takers.isEmpty()) {
                int pick = takers.get(0);
                for (int i : takers) {
                    if (runs.get(i)[1] < runs.get(pick)[1]) pick = i;  // the shortest run that can take x
                }
                runs.get(pick)[0] = x;
                runs.get(pick)[1]++;
            } else {
                runs.add(new int[]{x, 1});
            }
        }
        for (int[] run : runs) {
            if (run[1] < 3) return false;
        }
        return true;
    }
}
