class Solution {
    public int[] sortItems(int n, int m, int[] group, List<List<Integer>> beforeItems) {
        // Each ungrouped item gets a group of its own, numbered after the real groups.
        int[] groupOf = new int[n];
        int spare = m;
        for (int i = 0; i < n; i++) {
            groupOf[i] = group[i] == -1 ? spare++ : group[i];
        }
        int total = spare;

        List<List<Integer>> itemNext = emptyLists(n);
        int[] itemNeed = new int[n];
        List<List<Integer>> groupNext = emptyLists(total);
        int[] groupNeed = new int[total];
        for (int item = 0; item < n; item++) {
            for (int before : beforeItems.get(item)) {
                itemNext.get(before).add(item);
                itemNeed[item]++;
                int beforeGroup = groupOf[before];
                int itemGroup = groupOf[item];
                if (beforeGroup != itemGroup) {
                    groupNext.get(beforeGroup).add(itemGroup);
                    groupNeed[itemGroup]++;
                }
            }
        }

        List<Integer> itemOrder = orderNodes(itemNext, itemNeed);
        List<Integer> groupOrder = orderNodes(groupNext, groupNeed);
        if (itemOrder == null || groupOrder == null) return new int[0];

        // Read in item order, so each group's members come out in item order too.
        List<List<Integer>> members = emptyLists(total);
        for (int v : itemOrder) members.get(groupOf[v]).add(v);
        int[] result = new int[n];
        int size = 0;
        for (int placed : groupOrder) {
            List<Integer> block = members.get(placed);
            for (int v : block) result[size++] = v;
        }
        return result;
    }

    private List<Integer> orderNodes(List<List<Integer>> nextNodes, int[] need) {
        // One list is both the waiting line and the result. It starts with the free nodes. We walk it from
        // the front, and a node that becomes free is added at the end, so this same loop reaches it later.
        List<Integer> order = new ArrayList<>();
        for (int v = 0; v < need.length; v++) {
            if (need[v] == 0) order.add(v);
        }
        for (int at = 0; at < order.size(); at++) {
            for (int w : nextNodes.get(order.get(at))) {
                need[w]--;
                if (need[w] == 0) order.add(w);
            }
        }
        return order.size() == need.length ? order : null;
    }

    private List<List<Integer>> emptyLists(int count) {
        List<List<Integer>> lists = new ArrayList<>();
        for (int i = 0; i < count; i++) lists.add(new ArrayList<>());
        return lists;
    }
}
