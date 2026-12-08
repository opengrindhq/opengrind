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
                for (int i = 0; i < need / 2; i++) original.add(0);
                count.put(0, 0);
                continue;
            }
            int partner = count.getOrDefault(2 * value, 0);
            if (partner < need) return new int[0];
            count.put(2 * value, partner - need);
            for (int i = 0; i < need; i++) original.add(value);
            count.put(value, 0);
        }
        int[] result = new int[original.size()];
        for (int i = 0; i < result.length; i++) result[i] = original.get(i);
        return result;
    }
}
