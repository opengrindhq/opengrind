#include <vector>
using namespace std;

class ProgressionArray {
public:
    ProgressionArray(vector<int>& arr) : arr(arr.begin(), arr.end()) {}

    void update(int l, int r, int val) {
        for (int i = l - 1; i < r; i++) {
            arr[i] += val + (i - (l - 1));
        }
    }

    long long rangeSum(int l, int r) {
        long long total = 0;
        for (int i = l - 1; i < r; i++) {
            total += arr[i];
        }
        return total;
    }

private:
    vector<long long> arr;
};
