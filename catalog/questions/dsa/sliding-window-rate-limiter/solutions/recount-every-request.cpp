#include <vector>
using namespace std;

class Solution {
public:
    vector<bool> allowRequests(vector<int>& userIds, vector<int>& times, int limit, int window) {
        vector<bool> answers;
        for (int i = 0; i < (int)userIds.size(); i++) {
            int user = userIds[i];
            int now = times[i];
            int start = now - window;  // times at start or before are too old
            int count = 0;
            bool refused = false;
            for (int j = 0; j <= i; j++) {
                if (userIds[j] != user) {
                    continue;
                }
                if (times[j] > start) {
                    count++;
                }
                if (j < i && !answers[j]) {
                    refused = true;
                }
            }
            bool allowed = count <= limit && !refused;
            answers.push_back(allowed);
        }
        return answers;
    }
};
