class Solution {
    public int[] maxNumber(int[] nums1, int[] nums2, int k) {
        int[] best = new int[0];
        for (int take1 = Math.max(0, k - nums2.length); take1 <= Math.min(nums1.length, k); take1++) {
            int[] pick1 = bestOfLength(nums1, take1);
            int[] pick2 = bestOfLength(nums2, k - take1);
            int[] candidate = mergeDigits(pick1, pick2);
            if (compareLists(candidate, best) > 0) best = candidate;
        }
        return best;
    }

    static int[] bestOfLength(int[] digits, int length) {
        int spare = digits.length - length;
        int[] stack = new int[digits.length];
        int top = 0;
        for (int d : digits) {
            while (spare > 0 && top > 0 && stack[top - 1] < d) {
                top--;
                spare--;
            }
            stack[top++] = d;
        }
        return Arrays.copyOf(stack, length);
    }

    static int[] mergeDigits(int[] a, int[] b) {
        int[] out = new int[a.length + b.length];
        int i = 0, j = 0, o = 0;
        while (i < a.length || j < b.length) {
            if (compareTails(a, i, b, j) > 0) out[o++] = a[i++];
            else out[o++] = b[j++];
        }
        return out;
    }

    static int compareTails(int[] a, int i, int[] b, int j) {
        while (i < a.length && j < b.length) {
            if (a[i] != b[j]) return Integer.compare(a[i], b[j]);
            i++;
            j++;
        }
        // The tail that still has digits left is the bigger one.
        return Integer.compare(a.length - i, b.length - j);
    }

    static int compareLists(int[] x, int[] y) {
        for (int t = 0; t < Math.min(x.length, y.length); t++) {
            if (x[t] != y[t]) return Integer.compare(x[t], y[t]);
        }
        return Integer.compare(x.length, y.length);
    }
}
