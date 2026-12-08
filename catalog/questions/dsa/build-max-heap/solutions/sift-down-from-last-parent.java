class Solution {
    public void buildMaxHeap(int[] arr) {
        int n = arr.length;
        for (int start = n / 2 - 1; start >= 0; start--) {
            int i = start;
            while (true) {
                int largest = i;
                int left = 2 * i + 1, right = 2 * i + 2;
                if (left < n && arr[left] > arr[largest]) largest = left;
                if (right < n && arr[right] > arr[largest]) largest = right;
                if (largest == i) break;
                int tmp = arr[i];
                arr[i] = arr[largest];
                arr[largest] = tmp;
                i = largest;
            }
        }
    }
}
