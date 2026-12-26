#include <algorithm>
#include <functional>
#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    int minSetSize(vector<int>& arr) {
        int half = arr.size() / 2;
        unordered_map<int, int> freq;
        for (int value : arr) freq[value]++;
        vector<int> counts;
        for (auto& entry : freq) counts.push_back(entry.second);
        sort(counts.begin(), counts.end(), greater<int>());
        int removed = 0, chosen = 0;
        for (int count : counts) {
            if (removed >= half) break;
            removed += count;
            chosen++;
        }
        return chosen;
    }
};
