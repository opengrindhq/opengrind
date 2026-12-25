class Solution {
public:
    int countTriplets(Node* head, int x) {
        vector<int> values;
        for (Node* node = head; node; node = node->next) values.push_back(node->val);
        int count = 0;
        int n = values.size();
        for (int i = 0; i < n; i++) {
            for (int j = i + 1; j < n; j++) {
                for (int k = j + 1; k < n; k++) {
                    if ((long long)values[i] + values[j] + values[k] == x) count++;
                }
            }
        }
        return count;
    }
};
