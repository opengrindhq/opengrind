class Solution {
    public int[] recoverArray(int[] nums) {
        int[] values = nums.clone();
        Arrays.sort(values);
        int lowest = values[0];
        List<Integer> distinct = new ArrayList<>();
        for (int i = 0; i < values.length; i++) {
            if (i == 0 || values[i] != values[i - 1]) distinct.add(values[i]);
        }
        for (int high : distinct) {
            int gap = high - lowest;
            if (gap <= 0 || gap % 2 != 0) continue;
            int k = gap / 2;
            Map<Integer, Integer> counts = new HashMap<>();
            for (int number : values) counts.merge(number, 1, Integer::sum);
            int[] arr = new int[values.length / 2];
            int size = 0;
            boolean ok = true;
            for (int value : distinct) {
                int copies = counts.get(value);
                if (copies == 0) continue;
                int partner = value + 2 * k;
                int free = counts.getOrDefault(partner, 0);
                int left = free - copies;
                if (left < 0) {
                    ok = false;
                    break;
                }
                counts.put(partner, left);
                counts.put(value, 0);
                for (int t = 0; t < copies; t++) arr[size++] = value + k;
            }
            if (ok) return arr;
        }
        return new int[0];
    }
}
