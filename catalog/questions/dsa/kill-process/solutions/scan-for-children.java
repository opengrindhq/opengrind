class Solution {
    public List<Integer> killProcess(int[] pid, int[] ppid, int kill) {
        List<Integer> killed = new ArrayList<>();
        Deque<Integer> pile = new ArrayDeque<>();
        pile.push(kill);
        while (!pile.isEmpty()) {
            int node = pile.pop();
            killed.add(node);
            // Read the whole list again to find the processes this one started.
            List<Integer> started = new ArrayList<>();
            for (int i = 0; i < pid.length; i++) {
                if (ppid[i] == node) started.add(pid[i]);
            }
            for (int child : started) pile.push(child);
        }
        Collections.sort(killed);
        return killed;
    }
}
