class Solution {
    public void mergeInPlace(int[] first, int[] second) {
        for (int i = 0; i < first.length; i++) {
            // The smallest value left is first[i] or the front of second.
            if (first[i] > second[0]) {
                int place = 0;
                int value = first[i];
                first[i] = second[0];
                second[0] = value;
                // Slide the value that came in until second is in order again.
                while (place + 1 < second.length && second[place] > second[place + 1]) {
                    place++;
                    second[place - 1] = second[place];
                    second[place] = value;
                }
            }
        }
    }
}
