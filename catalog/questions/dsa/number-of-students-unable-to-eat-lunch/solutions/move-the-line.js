function countStudents(students, sandwiches) {
  let line = students.slice();
  let head = 0;
  let top = 0;
  let refused = 0;
  // Once everyone still in line has refused the same sandwich, nothing can change.
  while (refused < line.length - head) {
    const student = line[head];
    head++;
    if (student === sandwiches[top]) {
      top++;
      refused = 0;
    } else {
      line.push(student);
      refused++;
    }
    // Drop the places already passed now and then, so the list stays short.
    if (head === students.length) {
      line = line.slice(head);
      head = 0;
    }
  }
  return line.length - head;
}
