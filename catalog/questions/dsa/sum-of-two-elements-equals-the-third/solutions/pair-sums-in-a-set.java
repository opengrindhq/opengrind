class Solution {
    public boolean hasTriplet(int[] arr) {
        Set<Integer> values = new HashSet<>();
        for (int x : arr) values.add(x);
        int n = arr.length;
        for (int i = 0; i < n; i++)
            for (int j = i + 1; j < n; j++) {
                int total = arr[i] + arr[j];
                if (values.contains(total)) return true;
            }
        return false;
    }
}
