#include <unordered_map>
#include <vector>
using namespace std;

class MajorityChecker {
    vector<int> arr;

public:
    MajorityChecker(vector<int>& arr) : arr(arr) {}

    int query(int left, int right, int threshold) {
        // Count every value in the window, then return the one that reaches the threshold.
        unordered_map<int, int> counts;
        for (int i = left; i <= right; i++) counts[arr[i]]++;
        for (auto& [value, copies] : counts) {
            if (copies >= threshold) return value;
        }
        return -1;
    }
};
