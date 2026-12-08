class Solution {
    public List<Integer> killProcess(int[] pid, int[] ppid, int kill) {
        Map<Integer, List<Integer>> children = new HashMap<>();
        for (int i = 0; i < pid.length; i++) {
            children.computeIfAbsent(ppid[i], k -> new ArrayList<>()).add(pid[i]);
        }
        List<Integer> killed = new ArrayList<>();
        Deque<Integer> pile = new ArrayDeque<>();
        pile.push(kill);
        while (!pile.isEmpty()) {
            int node = pile.pop();
            killed.add(node);
            for (int c : children.getOrDefault(node, List.of())) pile.push(c);
        }
        Collections.sort(killed);
        return killed;
    }
}
