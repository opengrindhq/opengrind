#include <string>
#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    string kthDistinct(vector<string>& arr, int k) {
        unordered_map<string, int> counts;
        for (const string& word : arr) {
            counts[word]++;
        }
        int found = 0;
        for (const string& word : arr) {
            if (counts[word] == 1) {
                found++;
                if (found == k) {
                    return word;
                }
            }
        }
        return "";
    }
};
