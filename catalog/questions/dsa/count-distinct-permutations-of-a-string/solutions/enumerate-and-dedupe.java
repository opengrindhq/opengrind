class Solution {
    public long countDistinctPermutations(String s) {
        int[] order = new int[s.length()];
        for (int i = 0; i < order.length; i++) order[i] = i;
        Set<String> found = new HashSet<>();
        do {  // an ordering of the positions, so equal letters stay apart
            StringBuilder word = new StringBuilder();
            for (int i : order) word.append(s.charAt(i));
            found.add(word.toString());
        } while (nextOrder(order));
        return found.size();
    }

    // Rearranges order into the next one in dictionary order, or returns false after the last.
    private boolean nextOrder(int[] order) {
        int a = order.length - 2;
        while (a >= 0 && order[a] > order[a + 1]) a--;
        if (a < 0) return false;
        int b = order.length - 1;
        while (order[b] < order[a]) b--;
        swap(order, a, b);
        for (int left = a + 1, right = order.length - 1; left < right; left++, right--) swap(order, left, right);
        return true;
    }

    private void swap(int[] order, int a, int b) {
        int held = order[a];
        order[a] = order[b];
        order[b] = held;
    }
}
