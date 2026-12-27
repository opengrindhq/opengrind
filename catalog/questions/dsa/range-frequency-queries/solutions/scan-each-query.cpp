#include <vector>
using namespace std;

class RangeFreqQuery {
public:
    RangeFreqQuery(vector<int>& arr) : arr(arr) {}

    int query(int left, int right, int value) {
        int count = 0;
        for (int i = left; i <= right; i++) {
            if (arr[i] == value) count++;
        }
        return count;
    }

private:
    vector<int> arr;
};
