import java.util.*;

class Solution {
    public List<List<Integer>> validArrangement(int[][] pairs) {
        Map<Integer, Deque<Integer>> leaving = new HashMap<>();
        Map<Integer, Integer> balance = new HashMap<>();
        for (int[] p : pairs) {
            leaving.computeIfAbsent(p[0], key -> new ArrayDeque<>()).push(p[1]);
            balance.merge(p[0], 1, Integer::sum);
            balance.merge(p[1], -1, Integer::sum);
        }
        int first = pairs[0][0];
        for (Map.Entry<Integer, Integer> entry : balance.entrySet()) {
            if (entry.getValue() == 1) {
                first = entry.getKey();
                break;
            }
        }

        Deque<Integer> stack = new ArrayDeque<>();
        stack.push(first);
        List<Integer> route = new ArrayList<>();
        while (!stack.isEmpty()) {
            int v = stack.peek();
            Deque<Integer> outs = leaving.get(v);
            if (outs != null && !outs.isEmpty()) {
                stack.push(outs.pop());
            } else {
                route.add(stack.pop());
            }
        }
        Collections.reverse(route);

        List<List<Integer>> result = new ArrayList<>();
        for (int i = 0; i + 1 < route.size(); i++) {
            result.add(Arrays.asList(route.get(i), route.get(i + 1)));
        }
        return result;
    }
}
