class Solution {
    public int canSortByParitySwaps(int[] arr) {
        int[] target = arr.clone();
        Arrays.sort(target);
        for (int parity = 0; parity < 2; parity++) {
            List<Integer> a = new ArrayList<>();
            List<Integer> b = new ArrayList<>();
            for (int x : arr) if (x % 2 == parity) a.add(x);
            for (int x : target) if (x % 2 == parity) b.add(x);
            if (!a.equals(b)) return 0;
        }
        return 1;
    }
}
