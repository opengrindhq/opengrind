import java.util.*;

class Solution {
    public long findTheArrayConcVal(int[] nums) {
        List<Integer> rest = new ArrayList<>();
        for (int num : nums) rest.add(num);
        long total = 0;
        while (!rest.isEmpty()) {
            String back = rest.size() > 1 ? String.valueOf(rest.remove(rest.size() - 1)) : "";
            String front = String.valueOf(rest.remove(0));  // every number behind it shifts one place
            String joined = front + back;
            total += Long.parseLong(joined);
        }
        return total;
    }
}
