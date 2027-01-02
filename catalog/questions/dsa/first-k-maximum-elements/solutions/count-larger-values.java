class Solution {
    public int[] maxKIndexes(int[] arr, int k) {
        List<Integer> res = new ArrayList<>();
        for (int i = 0; i < arr.length; i++) {
            int value = arr[i];
            Set<Integer> larger = new HashSet<>();
            for (int other : arr) {
                if (other > value) larger.add(other);
            }
            if (larger.size() < k) res.add(i);
        }
        int[] out = new int[res.size()];
        for (int j = 0; j < out.length; j++) out[j] = res.get(j);
        return out;
    }
}
