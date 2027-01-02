import java.util.ArrayDeque;
import java.util.ArrayList;
import java.util.Collections;
import java.util.Deque;
import java.util.HashSet;
import java.util.List;
import java.util.Set;

class Solution {
    private List<int[]> touchingPairs(String s) {
        int[] ends = new int[s.length()];
        Deque<Integer> waiting = new ArrayDeque<>();
        for (int i = 0; i < s.length(); i++) {
            if (s.charAt(i) == '1') {
                waiting.push(i);
            } else if (!waiting.isEmpty()) {
                ends[waiting.pop()] = i + 1;
            }
        }
        List<int[]> pairs = new ArrayList<>();
        for (int start = 0; start < s.length(); start++) {
            int middle = ends[start];
            if (middle > 0 && middle < s.length() && ends[middle] > 0) {
                pairs.add(new int[] {start, middle, ends[middle]});
            }
        }
        return pairs;
    }

    public String makeLargestSpecial(String s) {
        List<String> found = new ArrayList<>();
        Set<String> seen = new HashSet<>();
        found.add(s);
        seen.add(s);
        for (int next = 0; next < found.size(); next++) {
            String current = found.get(next);
            for (int[] pair : touchingPairs(current)) {
                int start = pair[0], middle = pair[1], end = pair[2];
                String first = current.substring(start, middle);
                String second = current.substring(middle, end);
                String swapped = current.substring(0, start) + second + first + current.substring(end);
                if (seen.add(swapped)) {
                    found.add(swapped);
                }
            }
        }
        return Collections.max(found);
    }
}
