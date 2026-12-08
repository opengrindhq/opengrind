class Solution {
    public int[] sortItems(int n, int m, int[] group, List<List<Integer>> beforeItems) {
        int[] groupOf = new int[n];
        int total = m;
        for (int i = 0; i < n; i++) {
            groupOf[i] = group[i] == -1 ? total++ : group[i];
        }
        List<List<Integer>> itemAdj = new ArrayList<>();
        List<List<Integer>> groupAdj = new ArrayList<>();
        for (int i = 0; i < n; i++) itemAdj.add(new ArrayList<>());
        for (int g = 0; g < total; g++) groupAdj.add(new ArrayList<>());
        int[] itemNeed = new int[n];
        int[] groupNeed = new int[total];
        for (int item = 0; item < n; item++) {
            for (int before : beforeItems.get(item)) {
                itemAdj.get(before).add(item);
                itemNeed[item]++;
                if (groupOf[before] != groupOf[item]) {
                    groupAdj.get(groupOf[before]).add(groupOf[item]);
                    groupNeed[groupOf[item]]++;
                }
            }
        }
        List<Integer> itemOrder = orderNodes(n, itemAdj, itemNeed);
        List<Integer> groupOrder = orderNodes(total, groupAdj, groupNeed);
        if (itemOrder == null || groupOrder == null) return new int[0];

        List<List<Integer>> members = new ArrayList<>();
        for (int g = 0; g < total; g++) members.add(new ArrayList<>());
        for (int item : itemOrder) members.get(groupOf[item]).add(item);
        int[] result = new int[n];
        int at = 0;
        for (int g : groupOrder) {
            for (int item : members.get(g)) result[at++] = item;
        }
        return result;
    }

    private List<Integer> orderNodes(int count, List<List<Integer>> adj, int[] need) {
        Deque<Integer> queue = new ArrayDeque<>();
        for (int v = 0; v < count; v++) {
            if (need[v] == 0) queue.add(v);
        }
        List<Integer> order = new ArrayList<>();
        while (!queue.isEmpty()) {
            int v = queue.poll();
            order.add(v);
            for (int w : adj.get(v)) {
                if (--need[w] == 0) queue.add(w);
            }
        }
        return order.size() == count ? order : null;
    }
}
