class Solution {
    public int canSortByParitySwaps(int[] arr) {
        int[] target = arr.clone();
        Arrays.sort(target);
        for (int parity = 0; parity < 2; parity++) {
            List<Integer> kept = new ArrayList<>();
            List<Integer> wanted = new ArrayList<>();
            for (int x : arr) if (x % 2 == parity) kept.add(x);
            for (int x : target) if (x % 2 == parity) wanted.add(x);
            if (!kept.equals(wanted)) return 0;
        }
        return 1;
    }
}
