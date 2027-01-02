class Solution {
    private static class Student {
        String name;
        int score;

        Student(String name, int score) {
            this.name = name;
            this.score = score;
        }
    }

    public List<String> studentsAboveCutoff(String[] names, int[] scores) {
        List<Student> students = new ArrayList<>();
        for (int j = 0; j < names.length; j++) students.add(new Student(names[j], scores[j]));
        int i = 0;
        while (i < students.size()) {
            int score = students.get(i).score;
            if (score > 80) {
                i++;
            } else {
                students.remove(i); // everyone after this place moves one place left
            }
        }
        List<String> left = new ArrayList<>();
        for (Student student : students) left.add(student.name);
        return left;
    }
}
