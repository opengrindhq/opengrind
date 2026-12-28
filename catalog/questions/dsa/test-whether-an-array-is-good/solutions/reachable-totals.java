class Solution {
    public boolean isGoodArray(int[] nums) {
        List<Integer> reached = new ArrayList<>();
        Set<Integer> seen = new HashSet<>();
        reached.add(0);
        seen.add(0);
        for (int i = 0; i < reached.size(); i++) {  // the list grows while we walk it
            int total = reached.get(i);
            if (total == 1) return true;
            for (int x : nums) {
                // Above 0, take one number away. Otherwise add one.
                int nxt = total > 0 ? total - x : total + x;
                if (seen.add(nxt)) reached.add(nxt);
            }
        }
        return false;
    }
}
