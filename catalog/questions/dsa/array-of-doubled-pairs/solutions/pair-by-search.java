import java.util.*;

class Solution {
    public boolean canReorderDoubled(int[] arr) {
        List<Integer> order = new ArrayList<>();
        for (int x : arr) order.add(x);
        order.sort((a, b) -> Math.abs(a) - Math.abs(b));
        List<Integer> rest = new ArrayList<>(order);
        while (!rest.isEmpty()) {
            int small = rest.remove(0);
            int twice = 2 * small;
            int found = rest.indexOf(twice);
            if (found == -1) return false;
            rest.remove(found);
        }
        return true;
    }
}
