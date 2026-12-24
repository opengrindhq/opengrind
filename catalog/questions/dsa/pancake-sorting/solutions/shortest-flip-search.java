class Solution {
    public int[] pancakeSort(int[] arr) {
        List<Integer> start = new ArrayList<>();
        for (int value : arr) start.add(value);
        List<Integer> target = new ArrayList<>(start);
        Collections.sort(target);
        // Breadth-first search over every arrangement the flips can reach, so the first route found is the shortest.
        Map<List<Integer>, List<Integer>> parent = new HashMap<>();
        Map<List<Integer>, Integer> used = new HashMap<>();
        parent.put(start, null);
        Queue<List<Integer>> queue = new ArrayDeque<>();
        queue.add(start);
        while (!queue.isEmpty()) {
            List<Integer> state = queue.remove();
            for (int k = 2; k <= state.size(); k++) {
                List<Integer> nxt = new ArrayList<>(state);
                Collections.reverse(nxt.subList(0, k));
                if (parent.containsKey(nxt)) continue;
                parent.put(nxt, state);
                used.put(nxt, k);
                if (nxt.equals(target)) {
                    LinkedList<Integer> flips = new LinkedList<>();
                    List<Integer> cur = nxt;
                    while (parent.get(cur) != null) {
                        flips.addFirst(used.get(cur));
                        cur = parent.get(cur);
                    }
                    return flips.stream().mapToInt(Integer::intValue).toArray();
                }
                queue.add(nxt);
            }
        }
        return new int[0];
    }
}
