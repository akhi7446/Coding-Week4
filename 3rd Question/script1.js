let num = parseInt(prompt("Enter a number:"));

console.log(`Multiplication Table of ${num} (x2 to x10):`);
for (let i = 2; i <= 10; i++) {
    console.log(`${num} x ${i} = ${num * i}`);
}
