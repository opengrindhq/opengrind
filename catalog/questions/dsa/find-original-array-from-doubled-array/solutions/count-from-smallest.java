class Solution {
    public int[] findOriginalArray(int[] changed) {
        if (changed.length % 2 == 1) return new int[0];
        TreeMap<Integer, Integer> count = new TreeMap<>();
        for (int x : changed) count.merge(x, 1, Integer::sum);
        List<Integer> original = new ArrayList<>();
        for (int value : new ArrayList<>(count.keySet())) {
            int need = count.get(value);
            if (need == 0) continue;
            if (value == 0) {
                if (need % 2 == 1) return new int[0];
                int pairs = need / 2;
                for (int i = 0; i < pairs; i++) original.add(0);
                count.put(0, 0);
                continue;
            }
            int partner = 2 * value;
            int available = count.getOrDefault(partner, 0);
            if (available < need) return new int[0];
            count.put(partner, available - need);
            for (int i = 0; i < need; i++) original.add(value);
            count.put(value, 0);
        }
        int[] result = new int[original.size()];
        for (int i = 0; i < result.length; i++) result[i] = original.get(i);
        return result;
    }
}
