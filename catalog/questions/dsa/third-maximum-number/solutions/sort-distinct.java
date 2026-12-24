import java.util.*;

class Solution {
    public int thirdMax(int[] nums) {
        Set<Integer> seen = new HashSet<>();
        for (int x : nums) seen.add(x);
        List<Integer> distinct = new ArrayList<>(seen);
        distinct.sort(Collections.reverseOrder());
        if (distinct.size() >= 3) return distinct.get(2);
        return distinct.get(0);
    }
}
