class Solution {
    public long maxStrength(int[] nums) {
        List<Integer> positives = new ArrayList<>();
        List<Integer> negatives = new ArrayList<>();
        boolean hasZero = false;
        for (int x : nums) {
            if (x > 0) {
                positives.add(x);
            } else if (x < 0) {
                negatives.add(x);
            } else {
                hasZero = true;
            }
        }
        Collections.sort(negatives);  // most negative first
        // Leave out the negative closest to zero: it costs the least size.
        if (negatives.size() % 2 == 1) negatives.remove(negatives.size() - 1);
        long product = 1;
        boolean chosenAny = false;
        for (int x : positives) {
            product *= x;
            chosenAny = true;
        }
        for (int x : negatives) {
            product *= x;
            chosenAny = true;
        }
        if (!chosenAny) {
            // Nothing positive and no pair of negatives: a zero beats any negative value.
            if (hasZero) return 0;
            long largest = nums[0];
            for (int x : nums) largest = Math.max(largest, x);
            return largest;
        }
        return product;
    }
}
