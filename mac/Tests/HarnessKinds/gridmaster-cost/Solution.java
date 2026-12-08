class Solution {
    private static final int[] DX = {-1, 1, 0, 0};
    private static final int[] DY = {0, 0, -1, 1};
    private static final char[] DIR = {'U', 'D', 'L', 'R'};
    private static final char[] BACK = {'D', 'U', 'R', 'L'};
    private final Map<String, Integer> cost = new HashMap<>();
    private String target = null;

    public int minCost(GridMaster master) {
        cost.put("0,0", 0);
        explore(master, 0, 0);
        if (target == null) return -1;
        Map<String, Integer> dist = new HashMap<>();
        dist.put("0,0", 0);
        List<int[]> queue = new ArrayList<>();
        queue.add(new int[] {0, 0});
        for (int i = 0; i < queue.size(); i++) {
            int x = queue.get(i)[0], y = queue.get(i)[1];
            for (int k = 0; k < 4; k++) {
                String key = (x + DX[k]) + "," + (y + DY[k]);
                if (!cost.containsKey(key)) continue;
                int next = dist.get(x + "," + y) + cost.get(key);
                if (!dist.containsKey(key) || next < dist.get(key)) {
                    dist.put(key, next);
                    queue.add(new int[] {x + DX[k], y + DY[k]});
                }
            }
        }
        return dist.getOrDefault(target, -1);
    }

    private void explore(GridMaster master, int x, int y) {
        if (master.isTarget()) target = x + "," + y;
        for (int k = 0; k < 4; k++) {
            String key = (x + DX[k]) + "," + (y + DY[k]);
            if (!cost.containsKey(key) && master.canMove(DIR[k])) {
                cost.put(key, master.move(DIR[k]));
                explore(master, x + DX[k], y + DY[k]);
                master.move(BACK[k]);
            }
        }
    }
}
