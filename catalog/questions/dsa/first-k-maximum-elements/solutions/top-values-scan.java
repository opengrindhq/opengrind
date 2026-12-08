class Solution {
    public int[] maxKIndexes(int[] arr, int k) {
        TreeSet<Integer> distinct = new TreeSet<>();
        for (int v : arr) distinct.add(v);
        Set<Integer> top = new HashSet<>();
        Iterator<Integer> it = distinct.descendingIterator();
        for (int i = 0; i < k; i++) top.add(it.next());
        List<Integer> res = new ArrayList<>();
        for (int i = 0; i < arr.length; i++) {
            if (top.contains(arr[i])) res.add(i);
        }
        int[] out = new int[res.size()];
        for (int j = 0; j < out.length; j++) out[j] = res.get(j);
        return out;
    }
}
