class Solution {
    public int[] findEvenNumbers(int[] digits) {
        int[] supply = new int[10];
        for (int d : digits) supply[d]++;
        List<Integer> result = new ArrayList<>();
        // Starting at 100 and stepping by 2 keeps the candidates even, with no leading zero, and in order.
        for (int number = 100; number < 1000; number += 2) {
            int[] need = new int[10];
            need[number / 100]++;
            need[number / 10 % 10]++;
            need[number % 10]++;
            boolean ok = true;
            for (int d = 0; d < 10; d++) {
                if (need[d] > supply[d]) ok = false;
            }
            if (ok) result.add(number);
        }
        int[] out = new int[result.size()];
        for (int i = 0; i < out.length; i++) out[i] = result.get(i);
        return out;
    }
}
