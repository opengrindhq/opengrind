#include <vector>
using namespace std;

class Solution {
public:
    vector<int> mergeSort(vector<int>& nums) {
        vector<int> result = nums;
        vector<int> buffer(nums.size());
        sortRange(result, buffer, 0, (int)result.size());
        return result;
    }

private:
    void sortRange(vector<int>& a, vector<int>& buffer, int lo, int hi) {
        if (hi - lo <= 1) {
            return;
        }
        int mid = (lo + hi) / 2;
        sortRange(a, buffer, lo, mid);
        sortRange(a, buffer, mid, hi);
        int i = lo, j = mid, k = lo;
        while (i < mid && j < hi) {
            int frontLeft = a[i];
            int frontRight = a[j];
            // On ties the left value goes first.
            if (frontLeft <= frontRight) {
                buffer[k++] = frontLeft;
                i++;
            } else {
                buffer[k++] = frontRight;
                j++;
            }
        }
        while (i < mid) {
            buffer[k++] = a[i++];
        }
        while (j < hi) {
            buffer[k++] = a[j++];
        }
        for (int t = lo; t < hi; t++) {
            a[t] = buffer[t];
        }
    }
};
