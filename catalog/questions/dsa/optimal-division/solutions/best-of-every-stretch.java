class Solution {
    public String optimalDivision(int[] nums) {
        int n = nums.length;
        // For the numbers from i to j: the largest and smallest value brackets can give, and how to write each.
        double[][] largest = new double[n][n];
        double[][] smallest = new double[n][n];
        String[][] largestText = new String[n][n];
        String[][] smallestText = new String[n][n];
        for (int k = 0; k < n; k++) {
            largest[k][k] = smallest[k][k] = nums[k];
            largestText[k][k] = smallestText[k][k] = String.valueOf(nums[k]);
        }

        for (int length = 2; length <= n; length++) {
            for (int i = 0; i + length <= n; i++) {
                int j = i + length - 1;
                double high = -1, low = Double.POSITIVE_INFINITY;
                int highCut = i, lowCut = i;
                // tried[cut] is the largest value when the last division comes right after position cut.
                double[] tried = new double[n];
                // The last division: the numbers from i to cut, divided by the numbers from cut + 1 to j.
                for (int cut = i; cut < j; cut++) {
                    tried[cut] = largest[i][cut] / smallest[cut + 1][j];
                    double small = smallest[i][cut] / largest[cut + 1][j];
                    if (tried[cut] > high) {
                        high = tried[cut];
                        highCut = cut;
                    }
                    if (small < low) {
                        low = small;
                        lowCut = cut;
                    }
                }
                largest[i][j] = high;
                smallest[i][j] = low;
                largestText[i][j] = largestText[i][highCut] + "/" + wrap(smallestText[highCut + 1][j]);
                smallestText[i][j] = smallestText[i][lowCut] + "/" + wrap(largestText[lowCut + 1][j]);
            }
        }
        return largestText[0][n - 1];
    }

    // A second part needs brackets only when it holds a division of its own.
    private String wrap(String text) {
        return text.contains("/") ? "(" + text + ")" : text;
    }
}
