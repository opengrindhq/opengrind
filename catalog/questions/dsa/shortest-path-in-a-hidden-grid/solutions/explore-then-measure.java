class Solution {
    public int shortestDistance(GridMaster master) {
        int[][] steps = {{-1, 0}, {0, 1}, {1, 0}, {0, -1}};
        char[] names = {'U', 'R', 'D', 'L'};
        char[] reverse = {'D', 'L', 'U', 'R'};
        Set<String> openCells = new HashSet<>();
        openCells.add("0,0");
        Set<String> blocked = new HashSet<>();
        List<String> targets = new ArrayList<>();
        if (master.isTarget()) targets.add("0,0");
        List<int[]> stack = new ArrayList<>();  // row, col, next direction to try
        stack.add(new int[] {0, 0, 0});
        Deque<Character> back = new ArrayDeque<>();  // the move back to the parent of each cell on the stack, except the first
        while (!stack.isEmpty()) {
            int[] frame = stack.get(stack.size() - 1);
            if (frame[2] == 4) {
                stack.remove(stack.size() - 1);
                if (!back.isEmpty()) master.move(back.pop());
                continue;
            }
            int d = frame[2]++;
            int r = frame[0] + steps[d][0], c = frame[1] + steps[d][1];
            String key = r + "," + c;
            if (openCells.contains(key) || blocked.contains(key)) continue;
            if (master.canMove(names[d])) {
                master.move(names[d]);
                openCells.add(key);
                if (master.isTarget()) targets.add(key);
                stack.add(new int[] {r, c, 0});
                back.push(reverse[d]);
            } else {
                blocked.add(key);
            }
        }
        if (targets.isEmpty()) return -1;
        Map<String, Integer> dist = new HashMap<>();
        dist.put("0,0", 0);
        List<int[]> queue = new ArrayList<>();
        queue.add(new int[] {0, 0});
        for (int i = 0; i < queue.size(); i++) {
            int r = queue.get(i)[0], c = queue.get(i)[1];
            for (int[] s : steps) {
                String key = (r + s[0]) + "," + (c + s[1]);
                if (openCells.contains(key) && !dist.containsKey(key)) {
                    dist.put(key, dist.get(r + "," + c) + 1);
                    queue.add(new int[] {r + s[0], c + s[1]});
                }
            }
        }
        return dist.getOrDefault(targets.get(0), -1);
    }
}
