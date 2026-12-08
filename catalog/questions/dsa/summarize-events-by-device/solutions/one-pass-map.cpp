#include <string>
#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> summarizeEvents(vector<string>& deviceIds, vector<int>& timestamps) {
        unordered_map<string, int> latest, count;
        for (size_t i = 0; i < deviceIds.size(); i++) {
            const string& d = deviceIds[i];
            count[d]++;
            if (!latest.count(d) || timestamps[i] > latest[d]) {
                latest[d] = timestamps[i];
            }
        }
        vector<string> out;
        for (auto& kv : latest) {
            out.push_back(kv.first + " " + to_string(kv.second) + " " + to_string(count[kv.first]));
        }
        return out;
    }
};
