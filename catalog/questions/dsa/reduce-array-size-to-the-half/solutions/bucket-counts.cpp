#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    int minSetSize(vector<int>& arr) {
        int half = arr.size() / 2;
        unordered_map<int, int> freq;
        for (int value : arr) freq[value]++;
        // buckets[c] is how many values appear exactly c times.
        vector<int> buckets(arr.size() + 1, 0);
        for (auto& entry : freq) buckets[entry.second]++;
        int removed = 0, chosen = 0;
        for (int count = (int)arr.size(); count >= 1; count--) {
            for (int t = 0; t < buckets[count]; t++) {
                if (removed >= half) return chosen;
                removed += count;
                chosen++;
            }
        }
        return chosen;
    }
};
