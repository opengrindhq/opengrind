class Solution {
public:
    int minOperations(int n) {
        vector<int> boxes(n);
        for (int i = 0; i < n; i++) boxes[i] = 2 * i + 1;
        int moves = 0;
        while (true) {
            int top = max_element(boxes.begin(), boxes.end()) - boxes.begin();
            int bottom = min_element(boxes.begin(), boxes.end()) - boxes.begin();
            if (boxes[top] == boxes[bottom]) return moves;
            boxes[top] -= 1;
            boxes[bottom] += 1;
            moves += 1;
        }
    }
};
