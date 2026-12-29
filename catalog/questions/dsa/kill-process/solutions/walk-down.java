class Solution {
    public List<Integer> killProcess(int[] pid, int[] ppid, int kill) {
        Map<Integer, List<Integer>> children = new HashMap<>();
        for (int i = 0; i < pid.length; i++) {
            int child = pid[i];
            int parent = ppid[i];
            List<Integer> siblings = children.computeIfAbsent(parent, k -> new ArrayList<>());
            siblings.add(child);
        }
        List<Integer> killed = new ArrayList<>();
        Deque<Integer> pile = new ArrayDeque<>();
        pile.push(kill);
        while (!pile.isEmpty()) {
            int node = pile.pop();
            killed.add(node);
            List<Integer> started = children.getOrDefault(node, List.of());
            for (int child : started) pile.push(child);
        }
        Collections.sort(killed);
        return killed;
    }
}
