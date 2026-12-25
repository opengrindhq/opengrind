import java.util.HashSet;
import java.util.Set;

class Solution {
    public boolean canBeValid(String s, String locked) {
        Set<Integer> reachable = new HashSet<>();  // the open counts some choice can leave
        reachable.add(0);
        for (int i = 0; i < s.length(); i++) {
            int[] steps;
            if (locked.charAt(i) == '1') steps = new int[] {s.charAt(i) == '(' ? 1 : -1};
            else steps = new int[] {1, -1};
            Set<Integer> next = new HashSet<>();
            for (int b : reachable)
                for (int d : steps)
                    if (b + d >= 0) next.add(b + d);
            reachable = next;
            if (reachable.isEmpty()) return false;
        }
        return reachable.contains(0);
    }
}
