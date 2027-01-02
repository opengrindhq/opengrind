class Solution {
    public int[] maxKIndexes(int[] arr, int k) {
        Set<Integer> distinct = new HashSet<>();
        for (int value : arr) distinct.add(value);
        List<Integer> ordered = new ArrayList<>(distinct);
        ordered.sort(Collections.reverseOrder());
        Set<Integer> top = new HashSet<>(ordered.subList(0, k));
        List<Integer> res = new ArrayList<>();
        for (int i = 0; i < arr.length; i++) {
            int value = arr[i];
            if (top.contains(value)) res.add(i);
        }
        int[] out = new int[res.size()];
        for (int j = 0; j < out.length; j++) out[j] = res.get(j);
        return out;
    }
}
